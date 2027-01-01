#include <vector>
#include <string>
using namespace std;

class Solution {
public:
    vector<int> numberBrackets(string& s) {
        vector<int> out;
        vector<bool> paired(s.size(), false);
        int nextNumber = 1;
        for (int i = 0; i < (int)s.size(); i++) {
            if (s[i] == '(') {
                out.push_back(nextNumber);
                nextNumber++;
            } else {
                int j = i - 1;
                while (paired[j]) {
                    j--;
                }
                int number = out[j];
                out.push_back(number);
                paired[i] = true;
                paired[j] = true;
            }
        }
        return out;
    }
};
