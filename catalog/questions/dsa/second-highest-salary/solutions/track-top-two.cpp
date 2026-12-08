#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string secondHighestSalary(vector<string>& names, vector<int>& salaries) {
        int best = -1, second = -1;
        string bestName, secondName;
        for (size_t i = 0; i < names.size(); i++) {
            int salary = salaries[i];
            if (salary > best) {
                second = best;
                secondName = bestName;
                best = salary;
                bestName = names[i];
            } else if (salary < best && salary > second) {
                second = salary;
                secondName = names[i];
            }
        }
        return second >= 0 ? secondName : "";
    }
};
