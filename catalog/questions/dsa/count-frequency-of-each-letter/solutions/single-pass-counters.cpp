#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> letterFrequencies(string s) {
        vector<int> counts(26, 0);
        for (char ch : s) {
            int slot = ch - 'a';
            counts[slot]++;
        }
        return counts;
    }
};
