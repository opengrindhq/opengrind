#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int longestPalindrome(vector<string>& words) {
        unordered_map<string, int> counts;
        for (const string& w : words) counts[w]++;
        int total = 0;
        bool hasMiddle = false;
        for (const auto& entry : counts) {
            const string& word = entry.first;
            int copies = entry.second;
            string reverse(word.rbegin(), word.rend());
            auto it = counts.find(reverse);
            int reverseCopies = (it == counts.end()) ? 0 : it->second;
            int pairs = 0;
            int spare = 0;  // 1 when a copy is left that could stand in the middle
            if (word == reverse) {
                pairs = copies / 2;
                spare = copies % 2;
            } else if (word < reverse) {  // count each pair at one of its two words only
                pairs = min(copies, reverseCopies);
            }
            total += pairs * 4;
            if (spare == 1) hasMiddle = true;
        }
        return total + (hasMiddle ? 2 : 0);
    }
};
