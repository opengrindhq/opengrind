using namespace std;

class Solution {
public:
    int maxContainers(int n, int w, int maxWeight) {
        int cells = n * n;
        int allowed = maxWeight / w;
        int most = min(cells, allowed);
        return most;
    }
};
