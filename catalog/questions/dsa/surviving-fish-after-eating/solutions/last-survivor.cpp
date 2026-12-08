#include <vector>
using namespace std;

class Solution {
public:
    int countSurvivors(vector<int>& fishes) {
        int count = 1;
        int last = fishes[0];
        for (size_t i = 1; i < fishes.size(); i++) {
            if (last > fishes[i]) continue;
            last = fishes[i];
            count++;
        }
        return count;
    }
};
