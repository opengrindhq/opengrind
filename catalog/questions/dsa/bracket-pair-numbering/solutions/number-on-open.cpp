#include <vector>
#include <string>
using namespace std;

class Solution {
public:
    vector<int> numberBrackets(string& s) {
        vector<int> out;
        vector<int> openNumbers;
        int nextNumber = 1;
        for (char ch : s) {
            if (ch == '(') {
                out.push_back(nextNumber);
                openNumbers.push_back(nextNumber);
                nextNumber++;
            } else {
                out.push_back(openNumbers.back());
                openNumbers.pop_back();
            }
        }
        return out;
    }
};
