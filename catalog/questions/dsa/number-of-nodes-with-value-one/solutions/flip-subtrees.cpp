#include <vector>
using namespace std;

class Solution {
public:
    int countOnes(int n, vector<int>& queries) {
        vector<int> value(n + 1, 0);
        for (int q : queries) {
            vector<int> stack = {q};
            while (!stack.empty()) {
                int v = stack.back();
                stack.pop_back();
                value[v] ^= 1;
                for (int c : {2 * v, 2 * v + 1}) {
                    if (c <= n) stack.push_back(c);
                }
            }
        }
        int total = 0;
        for (int x : value) total += x;
        return total;
    }
};
