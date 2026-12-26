#include <vector>
using namespace std;

class Solution {
public:
    long long countPairs(vector<int>& arr) {
        long long total = 0;
        int n = arr.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                bool matches = arr[i] == -arr[j];
                if (matches) total++;
            }
        }
        return total;
    }
};
