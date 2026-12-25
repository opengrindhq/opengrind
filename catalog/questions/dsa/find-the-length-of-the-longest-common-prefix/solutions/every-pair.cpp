#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestCommonPrefix(vector<int>& arr1, vector<int>& arr2) {
        int best = 0;
        for (int x : arr1) {
            for (int y : arr2) {
                string a = to_string(x), b = to_string(y);
                int length = 0;
                while (length < (int)min(a.size(), b.size()) && a[length] == b[length]) length++;
                best = max(best, length);
            }
        }
        return best;
    }
};
