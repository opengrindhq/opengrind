import json

from django.http import JsonResponse
from django.views.decorators.csrf import csrf_exempt

from notes.service import service


@csrf_exempt
def notes(request):
    if request.method == "POST":
        body = json.loads(request.body or b"{}")
        try:
            return JsonResponse(service.create(body.get("title")), status=201)
        except ValueError as e:
            return JsonResponse({"error": str(e)}, status=400)
    return JsonResponse(service.list(), safe=False)


@csrf_exempt
def archive(request, note_id):
    try:
        return JsonResponse(service.archive(note_id))
    except KeyError:
        return JsonResponse({"error": "not found"}, status=404)
