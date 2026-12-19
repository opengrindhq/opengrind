#include <algorithm>
#include <map>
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
        map<char, vector<char>> after;  // the letters each one must come before
        map<char, int> waiting;         // how many letters must still come before each one
        for (char c : letters) {
            after[c] = {};
            waiting[c] = 0;
        }
        for (auto [x, y] : arrows) {
            after[x].push_back(y);
            waiting[y]++;
        }
        vector<char> ready;
        for (char c : letters) {
            if (waiting[c] == 0) ready.push_back(c);
        }
        string order;
        while (!ready.empty()) {
            char placed = ready.back();
            ready.pop_back();
            order.push_back(placed);
            for (char later : after[placed]) {
                waiting[later]--;
                if (waiting[later] == 0) ready.push_back(later);
            }
        }
        return (int)order.size() == k ? order : "";
    }
};
