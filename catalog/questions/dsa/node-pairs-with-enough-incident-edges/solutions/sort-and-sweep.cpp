#include <algorithm>
#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countPairs(int n, vector<vector<int>>& edges, vector<int>& queries) {
        vector<int> degree(n + 1, 0);
        map<pair<int, int>, int> shared;
        for (auto& e : edges) {
            degree[e[0]]++;
            degree[e[1]]++;
            shared[make_pair(min(e[0], e[1]), max(e[0], e[1]))]++;
        }
        vector<int> roadCounts(degree.begin() + 1, degree.end());
        sort(roadCounts.begin(), roadCounts.end());
        // A joined pair's plain sum counts its shared roads twice. Keep the sums and the true loads, both sorted.
        vector<int> sums, trueLoads;
        for (auto& entry : shared) {
            int a = entry.first.first, b = entry.first.second, both = entry.second;
            int joinedSum = degree[a] + degree[b];
            int load = joinedSum - both;
            sums.push_back(joinedSum);
            trueLoads.push_back(load);
        }
        sort(sums.begin(), sums.end());
        sort(trueLoads.begin(), trueLoads.end());
        vector<int> answers;
        for (int q : queries) {
            int count = 0;
            int lo = 0, hi = n - 1;
            while (lo < hi) {
                int partners = hi - lo;
                int pairSum = roadCounts[lo] + roadCounts[hi];
                if (pairSum > q) {
                    count += partners;
                    hi--;
                } else {
                    lo++;
                }
            }
            // The sweep counted joined pairs by their plain sum. Drop those whose true load is at most q.
            int bySum = countGreater(sums, q);
            int byLoad = countGreater(trueLoads, q);
            int wrong = bySum - byLoad;
            int answer = count - wrong;
            answers.push_back(answer);
        }
        return answers;
    }

private:
    static int countGreater(const vector<int>& sorted, int q) {
        return (int)(sorted.end() - upper_bound(sorted.begin(), sorted.end(), q));
    }
};
