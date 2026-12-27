#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
    long long walks(const vector<int>& locations, int finish, int city, int fuelLeft) {
        long long total = (city == finish) ? 1 : 0;  // the route that stops here
        for (int other = 0; other < (int)locations.size(); other++) {
            int cost = abs(locations[city] - locations[other]);
            if (other != city && cost <= fuelLeft) {
                total += walks(locations, finish, other, fuelLeft - cost);
            }
        }
        return total;
    }

public:
    int countRoutes(vector<int>& locations, int start, int finish, int fuel) {
        return (int)(walks(locations, finish, start, fuel) % 1000000007LL);
    }
};
