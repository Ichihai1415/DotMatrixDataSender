#include <Adafruit_GFX.h> // 個別インストール必要
#include <P3RGB64x32MatrixPanel.h>

P3RGB64x32MatrixPanel matrix;

void setup() {
    Serial.begin(921600);
    matrix.begin();
}

#define WIDTH 128
#define HEIGHT 32
#define FRAME_SIZE (WIDTH * HEIGHT * 2)

uint16_t frame[HEIGHT][WIDTH];

void receiveFrame()
{

/*
    // 開始コード待ち
    while (true)
    {
        if (Serial.available() >= 2)
        {
            if (Serial.read() == 0x55 &&
                Serial.read() == 0xAA)
            {
                break;
            }
        }
        delay(1);
    }
for (int x = 0; x < WIDTH; x++)
{
    for (int y = 0; y < HEIGHT; y++)
    {
        while (Serial.available() < 2)
            {
                delay(1);
            }

            uint8_t low  = Serial.read();
            uint8_t high = Serial.read();

            frame[y][x] =
                (uint16_t)low |
                ((uint16_t)high << 8);
    }
}
matrix.fillScreen(0);
        for (int x = 0; x < WIDTH; x++)
    {
for (int y = 0; y < HEIGHT; y++)
        {
            matrix.drawPixel(
                x,
                y,
                frame[y][x]
            );
        }
    }



    return;

        for (int x = 0; x < WIDTH; x++)
    {
    for (int y = 0; y < HEIGHT; y++)
        {
            while (Serial.available() < 2)
            {
                delay(1);
            }

            uint8_t low = Serial.read();
            uint8_t high = Serial.read();

            uint16_t color =
                (uint16_t)low |
                ((uint16_t)high << 8);

            matrix.drawPixel(x, y, color);
        }
    }


 return;
*/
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