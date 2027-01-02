#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> equalSplitCuts(string text) {
        int n = text.size();
        int halfA = count(text.begin(), text.end(), 'a') / 2;
        int halfB = count(text.begin(), text.end(), 'b') / 2;
        unordered_map<long long, int> firstAt;  // both counts packed into one key -> the cut
        bool found = false;
        int bestI = 0, bestJ = 0;
        int pa = 0, pb = 0;
        for (int j = 0; j <= n; j++) {
            if (j > 0) {
                if (text[j - 1] == 'a') pa++;
                else pb++;
            }
            // Alice's piece ends at j, so these letters must come before her first cut.
            int needA = pa - halfA, needB = pb - halfB;
            if (needA >= 0 && needB >= 0) {
                auto it = firstAt.find((long long)needA * (n + 1) + needB);
                if (it != firstAt.end()) {
                    int i = it->second;
                    if (!found || i < bestI || (i == bestI && j < bestJ)) {
                        found = true;
                        bestI = i;
                        bestJ = j;
                    }
                }
            }
            firstAt.emplace((long long)pa * (n + 1) + pb, j);
        }
        return {bestI, bestJ};
    }
};
