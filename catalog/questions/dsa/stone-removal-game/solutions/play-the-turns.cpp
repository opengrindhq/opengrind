class Solution {
public:
    bool canAliceWin(int n) {
        int need = 10;
        bool bobToMove = false;
        while (need > 0 && n >= need) {
            n -= need;
            need--;
            bobToMove = !bobToMove;
        }
        return bobToMove;
    }
};
