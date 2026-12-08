#include <algorithm>
#include <map>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> equalSplitCuts(string text) {
        int n = text.size();
        int halfA = count(text.begin(), text.end(), 'a') / 2;
        int halfB = count(text.begin(), text.end(), 'b') / 2;
        map<pair<int, int>, int> firstAt;
        bool found = false;
        int bestI = 0, bestJ = 0;
        int pa = 0, pb = 0;
        for (int j = 0; j <= n; j++) {
            if (j > 0) {
                if (text[j - 1] == 'a') pa++;
                else pb++;
            }
            auto it = firstAt.find({pa - halfA, pb - halfB});
            if (it != firstAt.end()) {
                int i = it->second;
                if (!found || i < bestI || (i == bestI && j < bestJ)) {
                    found = true;
                    bestI = i;
                    bestJ = j;
                }
            }
            firstAt.emplace(make_pair(pa, pb), j);
        }
        return {bestI, bestJ};
    }
};
