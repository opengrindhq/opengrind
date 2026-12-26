#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string secondHighestSalary(vector<string>& names, vector<int>& salaries) {
        int top = -1, second = -1;
        string topName, secondName;
        for (size_t i = 0; i < names.size(); i++) {
            int salary = salaries[i];
            if (salary > top) {
                second = top;
                secondName = topName;
                top = salary;
                topName = names[i];
            } else if (salary < top && salary > second) {
                second = salary;
                secondName = names[i];
            }
        }
        return second >= 0 ? secondName : "";
    }
};
