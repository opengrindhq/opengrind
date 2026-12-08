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
        vector<int> sums, trueLoads;
        for (auto& entry : shared) {
            int s = degree[entry.first.first] + degree[entry.first.second];
            sums.push_back(s);
            trueLoads.push_back(s - entry.second);
        }
        sort(sums.begin(), sums.end());
        sort(trueLoads.begin(), trueLoads.end());
        vector<int> answers;
        for (int q : queries) {
            long long count = 0;
            int lo = 0, hi = n - 1;
            while (lo < hi) {
                if (roadCounts[lo] + roadCounts[hi] > q) {
                    count += hi - lo;
                    hi--;
                } else {
                    lo++;
                }
            }
            count -= countGreater(sums, q) - countGreater(trueLoads, q);
            answers.push_back((int)count);
        }
        return answers;
    }

private:
    static long long countGreater(const vector<int>& sorted, int q) {
        return (long long)(sorted.end() - upper_bound(sorted.begin(), sorted.end(), q));
    }
};
