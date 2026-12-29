#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<long long> minOperations(vector<int>& nums, vector<int>& queries) {
        vector<int> values(nums);
        sort(values.begin(), values.end());
        int n = (int)values.size();
        vector<long long> prefix(n + 1, 0);  // prefix[k] is the sum of the k smallest values
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + values[i];
        long long total = prefix[n];
        vector<long long> answers;
        answers.reserve(queries.size());
        for (long long target : queries) {
            // Binary search: how many values are at most the target?
            int left = 0, right = n;
            while (left < right) {
                int mid = (left + right) / 2;
                if (values[mid] <= target) left = mid + 1;
                else right = mid;
            }
            int smallCount = left;
            int largeCount = n - smallCount;
            long long smallSum = prefix[smallCount];
            long long largeSum = total - smallSum;
            long long smallBlock = smallCount * target;
            long long largeBlock = largeCount * target;
            long long rise = smallBlock - smallSum;  // steps up, for the values at most the target
            long long fall = largeSum - largeBlock;  // steps down, for the values above it
            answers.push_back(rise + fall);
        }
        return answers;
    }
};
