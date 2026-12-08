#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int mctFromLeafValues(vector<int>& arr) {
        // 1000 is larger than any leaf, so it never gets joined.
        vector<int> waiting = {1000};
        int result = 0;
        for (int a : arr) {
            while (waiting.back() <= a) {
                int mid = waiting.back();
                waiting.pop_back();
                result += mid * min(waiting.back(), a);
            }
            waiting.push_back(a);
        }
        while (waiting.size() > 2) {
            result += waiting.back() * waiting[waiting.size() - 2];
            waiting.pop_back();
        }
        return result;
    }
};
