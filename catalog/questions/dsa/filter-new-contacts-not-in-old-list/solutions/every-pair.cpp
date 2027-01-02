#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> filterNewContacts(vector<string>& oldNames, vector<string>& oldPhones, vector<string>& newNames, vector<string>& newPhones) {
        vector<int> keep;
        for (int i = 0; i < (int)newNames.size(); i++) {
            bool clash = false;
            for (int j = 0; j < (int)oldNames.size(); j++) {
                if (newNames[i] == oldNames[j] || newPhones[i] == oldPhones[j]) {
                    clash = true;
                    break;
                }
            }
            if (!clash) keep.push_back(i);
        }
        return keep;
    }
};
