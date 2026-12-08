#include <array>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool makeEqual(vector<string>& words) {
        array<int, 26> counts{};
        for (const string& w : words) {
            for (char ch : w) counts[ch - 'a']++;
        }
        int n = (int)words.size();
        for (int c : counts) {
            if (c % n != 0) return false;
        }
        return true;
    }
};
