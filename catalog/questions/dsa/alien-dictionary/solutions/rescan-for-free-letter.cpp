#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string alienOrder(vector<string>& words, int k) {
        vector<char> letters;
        for (int n = 0; n < k; n++) letters.push_back('a' + n);
        vector<pair<char, char>> arrows;  // (x, y): x comes before y, each fact once
        for (size_t w = 0; w + 1 < words.size(); w++) {
            const string& first = words[w];
            const string& second = words[w + 1];
            bool differs = false;
            for (size_t i = 0; i < first.size() && i < second.size(); i++) {
                char x = first[i], y = second[i];
                if (x != y) {
                    // The first letters that differ decide. The rest of the two words says nothing.
                    if (find(arrows.begin(), arrows.end(), make_pair(x, y)) == arrows.end()) arrows.push_back({x, y});
                    differs = true;
                    break;
                }
            }
            if (!differs && first.size() > second.size()) {
                return "";  // a word comes after a shorter word it starts with: no order can fix that
            }
        }
        string order;
        while ((int)order.size() < k) {
            char free = 0;
            for (char c : letters) {
                if (order.find(c) != string::npos) continue;
                // c is free when no arrow reaches it from a letter not yet placed
                bool held = false;
                for (auto [x, y] : arrows) {
                    if (y == c && order.find(x) == string::npos) {
                        held = true;
                        break;
                    }
                }
                if (!held) {
                    free = c;
                    break;
                }
            }
            if (free == 0) return "";
            order.push_back(free);
        }
        return order;
    }
};
