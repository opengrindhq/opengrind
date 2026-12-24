#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    void visit(int number, int n, vector<int>& out) {
        out.push_back(number);
        for (int digit = 0; digit < 10; digit++) {
            int child = number * 10 + digit;
            if (child > n) break;
            visit(child, n, out);
        }
    }

public:
    vector<int> lexicalOrder(int n) {
        vector<int> out;
        for (int first = 1; first <= min(9, n); first++) visit(first, n, out);
        return out;
    }
};
