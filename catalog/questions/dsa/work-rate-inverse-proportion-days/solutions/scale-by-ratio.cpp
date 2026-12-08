using namespace std;

class Solution {
public:
    double daysNeeded(int workersBefore, int daysBefore, int workersAfter) {
        return (double)workersBefore * daysBefore / workersAfter;
    }
};
