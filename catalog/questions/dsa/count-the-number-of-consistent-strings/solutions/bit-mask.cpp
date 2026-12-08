using namespace std;

class Solution {
public:
    int countConsistentStrings(string allowed, vector<string>& words) {
        int allowedBits = 0;
        for (char c : allowed) allowedBits |= 1 << (c - 'a');
        int count = 0;
        for (const string& word : words) {
            int bits = 0;
            for (char c : word) bits |= 1 << (c - 'a');
            if ((bits & ~allowedBits) == 0) count++;
        }
        return count;
    }
};
