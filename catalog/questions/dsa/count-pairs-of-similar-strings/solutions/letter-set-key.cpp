#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int similarPairs(vector<string>& words) {
        unordered_map<int, int> seen;  // letters -> how many earlier words use exactly those letters
        int pairs = 0;
        for (const string& word : words) {
            // One bit for each letter the word uses: a is bit 0, z is bit 25.
            int letters = 0;
            for (char c : word) {
                letters |= 1 << (c - 'a');
            }
            int before = seen[letters];
            pairs += before;
            seen[letters] = before + 1;
        }
        return pairs;
    }
};
