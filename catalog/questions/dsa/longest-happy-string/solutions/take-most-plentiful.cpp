#include <algorithm>
#include <map>
#include <string>
using namespace std;

class Solution {
public:
    string longestDiverseString(int a, int b, int c) {
        map<char, int> counts = {{'a', a}, {'b', b}, {'c', c}};
        string out;
        while (true) {
            int n = out.size();
            // Two equal letters at the end block that letter for this step.
            char blocked = n >= 2 && out[n - 1] == out[n - 2] ? out[n - 1] : ' ';
            string order = "abc";
            stable_sort(order.begin(), order.end(), [&](char x, char y) { return counts[x] > counts[y]; });
            char pick = ' ';
            for (char ch : order) {
                if (counts[ch] > 0 && ch != blocked) {
                    pick = ch;  // the biggest pile that may be used
                    break;
                }
            }
            if (pick == ' ') return out;
            out.push_back(pick);
            counts[pick]--;
        }
    }
};
