#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> filterNewContacts(vector<string>& oldNames, vector<string>& oldPhones, vector<string>& newNames, vector<string>& newPhones) {
        unordered_set<string> seenNames;
        unordered_set<string> seenPhones;
        for (int j = 0; j < (int)oldNames.size(); j++) {
            seenNames.insert(oldNames[j]);
            seenPhones.insert(oldPhones[j]);
        }
        vector<int> keep;
        for (int i = 0; i < (int)newNames.size(); i++) {
            bool nameSeen = seenNames.count(newNames[i]) > 0;
            bool phoneSeen = seenPhones.count(newPhones[i]) > 0;
            if (!nameSeen && !phoneSeen) keep.push_back(i);
        }
        return keep;
    }
};
