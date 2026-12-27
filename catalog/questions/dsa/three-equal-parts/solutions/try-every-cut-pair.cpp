#include <string>
#include <vector>
using namespace std;

class Solution {
    // The binary number read from arr[lo] up to, but not including, arr[hi], as its digits without the
    // zeros in front. Two such texts are equal exactly when the numbers are.
    string value(const vector<int>& arr, int lo, int hi) {
        while (lo < hi && arr[lo] == 0) lo++;
        string digits;
        for (int at = lo; at < hi; at++) digits += arr[at] == 1 ? '1' : '0';
        return digits;
    }

public:
    vector<int> threeEqualParts(vector<int>& arr) {
        int n = arr.size();
        for (int i = 0; i < n - 2; i++) {
            string first = value(arr, 0, i + 1);
            for (int j = i + 2; j < n; j++) {
                string second = value(arr, i + 1, j);
                string third = value(arr, j, n);
                if (first == second && second == third) return {i, j};
            }
        }
        return {-1, -1};
    }
};
