#include <vector>
using namespace std;

class Solution {
    // Can some `left` more numbers, from position `start` on, take the OR from `value` to `total`?
    bool reaches(const vector<int>& arr, int total, int start, int left, int value) {
        if (left == 0) return value == total;
        for (int i = start; i + left <= (int)arr.size(); i++) {
            if (reaches(arr, total, i + 1, left - 1, value | arr[i])) return true;
        }
        return false;
    }

public:
    int minSubsetForMaxOr(vector<int>& arr) {
        // OR-ing in one more number never removes a bit, so the largest OR takes every number.
        int total = 0;
        for (int x : arr) total |= x;
        // Every group of one size is tried before any larger group, so the first to reach total is the smallest.
        int n = (int)arr.size();
        for (int size = 0; size <= n; size++) {
            if (reaches(arr, total, 0, size, 0)) return size;
        }
        return n;
    }
};
