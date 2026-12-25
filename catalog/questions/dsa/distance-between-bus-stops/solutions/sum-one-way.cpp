#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int distanceBetweenBusStops(vector<int>& distance, int start, int destination) {
        int low = min(start, destination), high = max(start, destination);
        int oneWay = 0, total = 0;
        for (int i = 0; i < (int)distance.size(); i++) {
            total += distance[i];
            if (i >= low && i < high) oneWay += distance[i];
        }
        int otherWay = total - oneWay;
        return min(oneWay, otherWay);
    }
};
