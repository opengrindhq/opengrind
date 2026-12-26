#include <vector>
using namespace std;

class Solution {
public:
    int maximumPopulation(vector<vector<int>>& logs) {
        int bestYear = 1950, best = -1;
        for (int year = 1950; year <= 2050; year++) {
            int alive = 0;
            for (auto& log : logs) {
                if (log[0] <= year && year < log[1]) alive++;
            }
            if (alive > best) {
                best = alive;
                bestYear = year;
            }
        }
        return bestYear;
    }
};
