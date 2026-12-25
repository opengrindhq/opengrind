#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
    vector<int> parent;

    int find(int x) {
        while (parent[x] != x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    }

public:
    vector<int> lexicographicallySmallestArray(vector<int>& nums, int limit) {
        int n = nums.size();
        parent.resize(n);
        for (int i = 0; i < n; i++) {
            parent[i] = i;
        }

        // Positions whose values are within the limit can trade, so they go in one group.
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int gap = abs(nums[i] - nums[j]);
                if (gap <= limit) {
                    int root = find(j);
                    parent[find(i)] = root;
                }
            }
        }

        vector<vector<int>> groups(n);
        for (int pos = 0; pos < n; pos++) {
            groups[find(pos)].push_back(pos);
        }

        vector<int> answer = nums;
        for (const vector<int>& positions : groups) {
            vector<int> values;
            for (int pos : positions) {
                values.push_back(nums[pos]);
            }
            sort(values.begin(), values.end());
            for (size_t t = 0; t < positions.size(); t++) {
                int pos = positions[t];
                int value = values[t];
                answer[pos] = value;
            }
        }
        return answer;
    }
};
