#include <vector>
using namespace std;

class Solution {
public:
    int buyChoco(vector<int>& prices, int money) {
        const int none = 1000000;
        int first = none, second = none;
        for (int p : prices) {
            if (p < first) {
                second = first;
                first = p;
            } else if (p < second) {
                second = p;
            }
        }
        int cost = first + second;
        return cost <= money ? money - cost : money;
    }
};
