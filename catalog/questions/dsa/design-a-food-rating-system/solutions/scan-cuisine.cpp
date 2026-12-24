#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class FoodRatings {
    unordered_map<string, int> rating;
    unordered_map<string, vector<string>> foodsIn;

public:
    FoodRatings(vector<string>& foods, vector<string>& cuisines, vector<int>& ratings) {
        for (size_t i = 0; i < foods.size(); i++) {
            rating[foods[i]] = ratings[i];
            foodsIn[cuisines[i]].push_back(foods[i]);
        }
    }

    void changeRating(string food, int newRating) {
        rating[food] = newRating;
    }

    string highestRated(string cuisine) {
        string best;  // empty until the first food is read
        for (const string& food : foodsIn[cuisine]) {
            if (best.empty()) {
                best = food;
                continue;
            }
            int r = rating[food], b = rating[best];
            if (r > b || (r == b && food < best)) best = food;
        }
        return best;
    }
};
