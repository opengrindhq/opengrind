#include <vector>
using namespace std;

class Solution {
public:
    int smallestUnreachable(vector<int>& arr) {
        long long reach = 0;
        for (int a : arr) {
            if (a > reach + 1) break;
            reach += a;
        }
        return (int)(reach + 1);
    }
};
