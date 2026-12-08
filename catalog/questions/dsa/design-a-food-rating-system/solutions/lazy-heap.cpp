#include <map>
#include <queue>
#include <string>
#include <vector>
using namespace std;

class FoodRatings {
    struct Entry {
        int rating;
        string name;
    };

    // The best entry compares greatest: higher rating first, then the smaller name.
    struct WorseFirst {
        bool operator()(const Entry& a, const Entry& b) const {
            if (a.rating != b.rating) return a.rating < b.rating;
            return a.name > b.name;
        }
    };

    map<string, int> rating;
    map<string, string> cuisineOf;
    map<string, priority_queue<Entry, vector<Entry>, WorseFirst>> heaps;

public:
    FoodRatings(vector<string>& foods, vector<string>& cuisines, vector<int>& ratings) {
        for (size_t i = 0; i < foods.size(); i++) {
            rating[foods[i]] = ratings[i];
            cuisineOf[foods[i]] = cuisines[i];
            heaps[cuisines[i]].push({ratings[i], foods[i]});
        }
    }

    void changeRating(string food, int newRating) {
        rating[food] = newRating;
        heaps[cuisineOf[food]].push({newRating, food});
    }

    string highestRated(string cuisine) {
        auto& heap = heaps[cuisine];
        // An entry is out of date once its food has been rated differently since the entry was pushed.
        while (heap.top().rating != rating[heap.top().name]) heap.pop();
        return heap.top().name;
    }
};
