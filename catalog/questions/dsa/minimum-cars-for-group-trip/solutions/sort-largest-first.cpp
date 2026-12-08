#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCars(int people, vector<int>& capacities) {
        vector<int> sorted = capacities;
        sort(sorted.rbegin(), sorted.rend());
        int cars = 0;
        long long seated = 0;
        for (int cap : sorted) {
            if (seated >= people) break;
            seated += cap;
            cars++;
        }
        return cars;
    }
};
