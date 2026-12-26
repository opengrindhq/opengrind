#include <vector>
using namespace std;

class Solution {
public:
    int smallestUnreachable(vector<int>& arr) {
        // Every value from 1 to reach can be made.
        long long reach = 0;
        for (int a : arr) {
            // Every later element is at least as big, so none can help make reach + 1.
            if (a > reach + 1) break;
            reach += a;
        }
        return (int)(reach + 1);
    }
};
