class Solution {
public:
    int totalItems(int x, int y, int z) {
        int coins = z;
        int paid = 0, free = 0;
        int toward = 0;  // paid items since the last free one
        while (coins >= y) {
            coins -= y;
            paid++;
            toward++;
            if (toward == x) {
                free++;
                toward = 0;
            }
        }
        return paid + free;
    }
};
