class Solution {
public:
    int minFlips(int a, int b, int c) {
        int flips = 0;
        for (int i = 0; i < 30; i++) {
            int x = (a >> i) & 1;
            int y = (b >> i) & 1;
            int z = (c >> i) & 1;
            if (z == 1) {
                // One flip is enough when either number needs a 1 here and neither has one.
                if (x == 0 && y == 0) flips++;
            } else {
                // Both numbers must hold a 0 here, so every 1 among them is flipped.
                flips += x + y;
            }
        }
        return flips;
    }
};
