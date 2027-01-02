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
        // When the loop stops, the player whose turn it is can't take it and loses.
        return bobToMove;
    }
};
