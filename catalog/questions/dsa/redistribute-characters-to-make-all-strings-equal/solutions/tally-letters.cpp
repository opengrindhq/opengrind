#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool makeEqual(vector<string>& words) {
        int n = (int)words.size();
        array<int, 26> counts{};
        for (const string& word : words) {
            for (char letter : word) counts[letter - 'a']++;
        }
        for (int count : counts) {
            int leftOver = count % n; // copies left over after giving every word the same number
            if (leftOver != 0) return false;
        }
        return true;
    }
};
