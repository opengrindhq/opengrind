#include <vector>
using namespace std;

class Solution {
public:
    long long countCompleteDayPairs(vector<int>& hours) {
        long long pairs = 0;
        int n = (int)hours.size();
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                long long combined = (long long)hours[i] + hours[j];
                int over = (int)(combined % 24);  // hours past the last whole day
                if (over == 0) pairs++;
            }
        }
        return pairs;
    }
};
