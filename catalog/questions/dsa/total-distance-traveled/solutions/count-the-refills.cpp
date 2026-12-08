using namespace std;

class Solution {
public:
    int distanceTraveled(int mainTank, int additionalTank) {
        int refills = min(additionalTank, (mainTank - 1) / 4);
        return 10 * (mainTank + refills);
    }
};
