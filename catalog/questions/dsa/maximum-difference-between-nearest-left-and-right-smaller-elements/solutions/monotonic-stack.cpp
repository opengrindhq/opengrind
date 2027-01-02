#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
    vector<int> smallerOnLeft(const vector<int>& arr) {
        int n = arr.size();
        vector<int> left(n, 0);
        vector<int> stack;  // positions whose values rise from bottom to top
        for (int i = 0; i < n; i++) {
            int value = arr[i];
            while (!stack.empty() && arr[stack.back()] >= value) stack.pop_back();
            if (!stack.empty()) left[i] = arr[stack.back()];
            stack.push_back(i);
        }
        return left;
    }

    vector<int> smallerOnRight(const vector<int>& arr) {
        int n = arr.size();
        vector<int> right(n, 0);
        vector<int> stack;
        for (int i = n - 1; i >= 0; i--) {
            int value = arr[i];
            while (!stack.empty() && arr[stack.back()] >= value) stack.pop_back();
            if (!stack.empty()) right[i] = arr[stack.back()];
            stack.push_back(i);
        }
        return right;
    }

public:
    int maxNearestSmallerDiff(vector<int>& arr) {
        vector<int> left = smallerOnLeft(arr);
        vector<int> right = smallerOnRight(arr);
        int best = 0;
        for (int i = 0; i < (int)arr.size(); i++) {
            int difference = abs(left[i] - right[i]);
            best = max(best, difference);
        }
        return best;
    }
};
