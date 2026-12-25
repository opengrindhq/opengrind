#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int lenLongestFibSubseq(vector<int>& arr) {
        int n = (int)arr.size();
        int best = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int a = arr[i], b = arr[j], last = j, length = 2;
                while (true) {
                    int want = a + b;
                    int k = last + 1;
                    while (k < n && arr[k] < want) k++;
                    if (k == n || arr[k] != want) break;
                    length++;
                    last = k;
                    a = b;
                    b = want;
                }
                if (length >= 3) best = max(best, length);
            }
        }
        return best;
    }
};
