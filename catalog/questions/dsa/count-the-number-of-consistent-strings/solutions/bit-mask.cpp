using namespace std;

class Solution {
public:
    int countConsistentStrings(string allowed, vector<string>& words) {
        int allowedBits = 0;
        for (char allowedLetter : allowed) allowedBits |= 1 << (allowedLetter - 'a');
        int count = 0;
        for (const string& word : words) {
            int wordBits = 0;
            for (char letter : word) wordBits |= 1 << (letter - 'a');
            int outside = wordBits & ~allowedBits;
            if (outside == 0) count++;
        }
        return count;
    }
};
