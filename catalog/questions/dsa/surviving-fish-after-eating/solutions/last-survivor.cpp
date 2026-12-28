#include <vector>
using namespace std;

class Solution {
public:
    int countSurvivors(vector<int>& fishes) {
        int count = 1; // nothing is left of the first fish, so nothing can eat it
        int last = fishes[0]; // the size of the last survivor so far
        for (size_t i = 1; i < fishes.size(); i++) {
            int size = fishes[i];
            if (last > size) continue; // the last survivor eats this fish and stays where it is
            last = size;
            count++;
        }
        return count;
    }
};
