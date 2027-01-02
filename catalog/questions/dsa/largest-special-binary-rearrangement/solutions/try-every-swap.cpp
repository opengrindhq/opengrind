#include <algorithm>
#include <array>
#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
    vector<array<int, 3>> touchingPairs(const string& s) {
        int n = (int)s.size();
        vector<int> ends(n, 0);
        vector<int> waiting;
        for (int i = 0; i < n; i++) {
            if (s[i] == '1') {
                waiting.push_back(i);
            } else if (!waiting.empty()) {
                ends[waiting.back()] = i + 1;
                waiting.pop_back();
            }
        }
        vector<array<int, 3>> pairs;
        for (int start = 0; start < n; start++) {
            int middle = ends[start];
            if (middle > 0 && middle < n && ends[middle] > 0) {
                pairs.push_back({start, middle, ends[middle]});
            }
        }
        return pairs;
    }

public:
    string makeLargestSpecial(string s) {
        vector<string> found = {s};
        unordered_set<string> seen = {s};
        for (size_t next = 0; next < found.size(); next++) {
            string current = found[next];
            for (auto [start, middle, end] : touchingPairs(current)) {
                string first = current.substr(start, middle - start);
                string second = current.substr(middle, end - middle);
                string swapped = current.substr(0, start) + second + first + current.substr(end);
                if (seen.insert(swapped).second) {
                    found.push_back(swapped);
                }
            }
        }
        return *max_element(found.begin(), found.end());
    }
};
