#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> maximumSegmentSum(vector<int>& nums, vector<int>& removeQueries) {
        int n = nums.size();
        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;
        vector<long long> total(n, 0);  // the sum of a group, kept at its root
        vector<bool> present(n, false);

        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };

        vector<long long> answer(n, 0);
        long long best = 0;
        for (int i = n - 1; i >= 0; i--) {
            // The present elements are exactly the ones removed after query i.
            answer[i] = best;
            int j = removeQueries[i];
            present[j] = true;
            total[j] = nums[j];
            best = max(best, total[j]);
            for (int k : {j - 1, j + 1}) {
                if (k >= 0 && k < n && present[k]) {
                    int a = find(j), b = find(k);
                    if (a != b) {
                        long long merged = total[a] + total[b];
                        parent[a] = b;
                        total[b] = merged;
                        best = max(best, merged);
                    }
                }
            }
        }
        return answer;
    }
};
