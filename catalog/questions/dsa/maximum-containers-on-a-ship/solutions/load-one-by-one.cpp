using namespace std;

class Solution {
public:
    int maxContainers(int n, int w, int maxWeight) {
        int loaded = 0;
        int weight = 0;
        for (int number = 1; number <= n * n; number++) {
            int total = weight + w;
            if (total > maxWeight) break;
            weight = total;
            loaded = number;
        }
        return loaded;
    }
};
