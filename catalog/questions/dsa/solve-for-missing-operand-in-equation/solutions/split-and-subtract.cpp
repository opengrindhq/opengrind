#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> solveMissing(vector<string>& equations) {
        vector<int> answers;
        for (const string& eq : equations) {
            size_t eqPos = eq.find('=');
            size_t plusPos = eq.find('+');
            string a = eq.substr(0, plusPos);
            string b = eq.substr(plusPos + 1, eqPos - plusPos - 1);
            int total = stoi(eq.substr(eqPos + 1));
            if (a == "x") {
                answers.push_back(total - stoi(b));
            } else {
                answers.push_back(total - stoi(a));
            }
        }
        return answers;
    }
};
