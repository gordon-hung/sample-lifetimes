using SampleLifetimes.Core;

namespace SampleLifetimes.ApiService.ViewModels;

public record TodolistViewModel(
	 Guid Id,
	 string Title,
	 string Content,
	 TodolistStatus Status,
	 DateTimeOffset CreatedAt,
	 DateTimeOffset UpdatedAt);
