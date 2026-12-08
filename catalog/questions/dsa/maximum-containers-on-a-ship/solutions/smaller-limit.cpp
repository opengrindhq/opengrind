using namespace std;

class Solution {
public:
    int maxContainers(int n, int w, int maxWeight) {
        // The deck has n * n cells; the weight limit allows maxWeight / w whole containers.
        return min(n * n, maxWeight / w);
    }
};
