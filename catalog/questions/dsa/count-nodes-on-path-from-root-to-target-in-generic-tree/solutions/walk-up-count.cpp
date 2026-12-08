#include <vector>
using namespace std;

class Solution {
public:
    int countPathToTarget(vector<int>& parents, int target) {
        int count = 1;
        int node = target;
        while (parents[node] != -1) {
            count++;
            node = parents[node];
        }
        return count;
    }
};
