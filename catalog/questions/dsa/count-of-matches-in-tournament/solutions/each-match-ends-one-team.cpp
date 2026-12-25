class Solution {
public:
    int numberOfMatches(int n) {
        // Every match puts its loser out, and only the champion stays.
        return n - 1;
    }
};
