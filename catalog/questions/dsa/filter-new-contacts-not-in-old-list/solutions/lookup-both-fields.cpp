#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> filterNewContacts(vector<string>& oldNames, vector<string>& oldPhones, vector<string>& newNames, vector<string>& newPhones) {
        unordered_set<string> names(oldNames.begin(), oldNames.end());
        unordered_set<string> phones(oldPhones.begin(), oldPhones.end());
        vector<int> keep;
        for (int i = 0; i < (int)newNames.size(); i++) {
            if (!names.count(newNames[i]) && !phones.count(newPhones[i])) keep.push_back(i);
        }
        return keep;
    }
};
