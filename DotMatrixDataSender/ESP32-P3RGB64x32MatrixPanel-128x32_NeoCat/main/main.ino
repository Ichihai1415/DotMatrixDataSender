#include <Adafruit_GFX.h> // 個別インストール必要
#include <P3RGB64x32MatrixPanel.h>

P3RGB64x32MatrixPanel matrix;

void setup() {
}

#define WIDTH 128
#define HEIGHT 32
#define FRAME_SIZE (WIDTH * HEIGHT * 2)

void receiveFrame()
{
    // 開始コード待ち
    while (true)
    {
        if (Serial.available() >= 2)
        {
            uint8_t b1 = Serial.read();

            if (b1 == 0x55)
            {
                uint8_t b2 = Serial.read();

                if (b2 == 0xAA)
                {
                    break;
                }
            }
        }

        delay(1);
    }

    // フレーム全体受信
    size_t received =
        Serial.readBytes(
            (char*)matrix.matrixbuff,
            FRAME_SIZE);

    if (received != FRAME_SIZE)
    {
        Serial.println("Frame Error");
    }
}


void loop()
{
    receiveFrame();
}