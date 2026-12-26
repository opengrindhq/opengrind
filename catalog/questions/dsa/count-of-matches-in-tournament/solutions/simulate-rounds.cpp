class Solution {
public:
    int numberOfMatches(int n) {
        int matches = 0;
        while (n > 1) {
            int played = n / 2;
            int bye = n % 2;  // an odd count leaves one team without a partner
            matches += played;
            n = played + bye;  // the winners move on, and so does the team with the bye
        }
        return matches;
    }
};
