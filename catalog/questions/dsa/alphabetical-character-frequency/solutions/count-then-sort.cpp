#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> charCounts(string s) {
        unordered_map<char, int> counts;
        for (char c : s) {
            if (c != ' ') counts[c]++;
        }
        vector<char> order;  // each different character once, lowest code first
        for (const auto& entry : counts) order.push_back(entry.first);
        sort(order.begin(), order.end());
        vector<string> out;
        for (char key : order) out.push_back(string(1, key) + " " + to_string(counts[key]));
        return out;
    }
};
