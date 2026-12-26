using namespace std;

class Solution {
public:
    int distanceTraveled(int mainTank, int additionalTank) {
        int rest = mainTank - 1;  // one litre is set aside
        int marks = rest / 4;     // a mark burns the one aside and 4 of the rest; the refill is the next one aside
        int refills = min(additionalTank, marks);  // the reserve may run out first
        return 10 * (mainTank + refills);
    }
};
