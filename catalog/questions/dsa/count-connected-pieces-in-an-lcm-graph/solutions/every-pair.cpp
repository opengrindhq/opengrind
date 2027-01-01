#include <vector>
using namespace std;

class Solution {
    long long gcd(long long a, long long b) {
        while (b) {
            long long rest = a % b;
            a = b;
            b = rest;
        }
        return a;
    }

public:
    int countComponents(vector<int>& nums, int threshold) {
        int n = nums.size();
        vector<int> parent(n);
        for (int i = 0; i < n; i++) parent[i] = i;
        auto find = [&](int x) {
            while (parent[x] != x) {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        };
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                // Divide first, and use 64 bits: this can reach 10^18.
                long long common = nums[i] / gcd(nums[i], nums[j]) * nums[j];
                if (common <= threshold) {
                    int rootI = find(i), rootJ = find(j);
                    if (rootI != rootJ) parent[rootI] = rootJ;
                }
            }
        }
        int groups = 0;
        for (int i = 0; i < n; i++)
            if (find(i) == i) groups++;
        return groups;
    }
};
