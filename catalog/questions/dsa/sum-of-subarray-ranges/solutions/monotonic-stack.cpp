#include <vector>
using namespace std;

class Solution {
public:
    long long subArrayRanges(vector<int>& nums) {
        // The total is the sum of every piece's largest value minus the sum of every piece's smallest.
        // The smallest values are the largest values of the negated list, with the sign flipped.
        long long largest = sumOfLargest(nums);
        vector<int> negated;
        for (int x : nums) negated.push_back(-x);
        return largest + sumOfLargest(negated);
    }

private:
    long long sumOfLargest(const vector<int>& values) {
        int n = values.size();
        vector<int> left(n), right(n);
        vector<int> stack;
        for (int i = 0; i < n; i++) {
            int value = values[i];
            while (!stack.empty() && values[stack.back()] < value) stack.pop_back();
            int before = stack.empty() ? -1 : stack.back();
            int starts = i - before;
            left[i] = starts;
            stack.push_back(i);
        }
        stack.clear();
        for (int i = n - 1; i >= 0; i--) {
            int value = values[i];
            // Ties go to the leftmost copy, so each piece is counted once.
            while (!stack.empty() && values[stack.back()] <= value) stack.pop_back();
            int after = stack.empty() ? n : stack.back();
            int ends = after - i;
            right[i] = ends;
            stack.push_back(i);
        }
        long long total = 0;
        for (int i = 0; i < n; i++) {
            long long value = values[i];
            long long pieces = (long long)left[i] * right[i];
            long long added = value * pieces;
            total += added;
        }
        return total;
    }
};
